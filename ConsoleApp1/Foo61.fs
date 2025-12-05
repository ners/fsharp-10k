namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo61 =
    | Foo of Foo60
    | Bar

[<RequireQualifiedAccess>]
module Foo61 =
    let foo: Foo61 = Foo61.Foo Foo60.foo

    let tryGetFoo (foo: Foo61) : Foo60 option =
        match foo with
        | Foo61.Foo foo -> Some foo
        | Foo61.Bar -> None
