namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo810 =
    | Foo of Foo809
    | Bar

[<RequireQualifiedAccess>]
module Foo810 =
    let foo: Foo810 = Foo810.Foo Foo809.foo

    let tryGetFoo (foo: Foo810) : Foo809 option =
        match foo with
        | Foo810.Foo foo -> Some foo
        | Foo810.Bar -> None
