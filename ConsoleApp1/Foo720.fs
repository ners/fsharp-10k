namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo720 =
    | Foo of Foo719
    | Bar

[<RequireQualifiedAccess>]
module Foo720 =
    let foo: Foo720 = Foo720.Foo Foo719.foo

    let tryGetFoo (foo: Foo720) : Foo719 option =
        match foo with
        | Foo720.Foo foo -> Some foo
        | Foo720.Bar -> None
