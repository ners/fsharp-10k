namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8720 =
    | Foo of Foo8719
    | Bar

[<RequireQualifiedAccess>]
module Foo8720 =
    let foo: Foo8720 = Foo8720.Foo Foo8719.foo

    let tryGetFoo (foo: Foo8720) : Foo8719 option =
        match foo with
        | Foo8720.Foo foo -> Some foo
        | Foo8720.Bar -> None
