namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1349 =
    | Foo of Foo1348
    | Bar

[<RequireQualifiedAccess>]
module Foo1349 =
    let foo: Foo1349 = Foo1349.Foo Foo1348.foo

    let tryGetFoo (foo: Foo1349) : Foo1348 option =
        match foo with
        | Foo1349.Foo foo -> Some foo
        | Foo1349.Bar -> None
