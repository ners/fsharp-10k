namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9182 =
    | Foo of Foo9181
    | Bar

[<RequireQualifiedAccess>]
module Foo9182 =
    let foo: Foo9182 = Foo9182.Foo Foo9181.foo

    let tryGetFoo (foo: Foo9182) : Foo9181 option =
        match foo with
        | Foo9182.Foo foo -> Some foo
        | Foo9182.Bar -> None
