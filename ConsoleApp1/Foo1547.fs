namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1547 =
    | Foo of Foo1546
    | Bar

[<RequireQualifiedAccess>]
module Foo1547 =
    let foo: Foo1547 = Foo1547.Foo Foo1546.foo

    let tryGetFoo (foo: Foo1547) : Foo1546 option =
        match foo with
        | Foo1547.Foo foo -> Some foo
        | Foo1547.Bar -> None
