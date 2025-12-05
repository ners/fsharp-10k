namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1704 =
    | Foo of Foo1703
    | Bar

[<RequireQualifiedAccess>]
module Foo1704 =
    let foo: Foo1704 = Foo1704.Foo Foo1703.foo

    let tryGetFoo (foo: Foo1704) : Foo1703 option =
        match foo with
        | Foo1704.Foo foo -> Some foo
        | Foo1704.Bar -> None
