namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1182 =
    | Foo of Foo1181
    | Bar

[<RequireQualifiedAccess>]
module Foo1182 =
    let foo: Foo1182 = Foo1182.Foo Foo1181.foo

    let tryGetFoo (foo: Foo1182) : Foo1181 option =
        match foo with
        | Foo1182.Foo foo -> Some foo
        | Foo1182.Bar -> None
