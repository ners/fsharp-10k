namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1371 =
    | Foo of Foo1370
    | Bar

[<RequireQualifiedAccess>]
module Foo1371 =
    let foo: Foo1371 = Foo1371.Foo Foo1370.foo

    let tryGetFoo (foo: Foo1371) : Foo1370 option =
        match foo with
        | Foo1371.Foo foo -> Some foo
        | Foo1371.Bar -> None
