namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo138 =
    | Foo of Foo137
    | Bar

[<RequireQualifiedAccess>]
module Foo138 =
    let foo: Foo138 = Foo138.Foo Foo137.foo

    let tryGetFoo (foo: Foo138) : Foo137 option =
        match foo with
        | Foo138.Foo foo -> Some foo
        | Foo138.Bar -> None
