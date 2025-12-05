namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2391 =
    | Foo of Foo2390
    | Bar

[<RequireQualifiedAccess>]
module Foo2391 =
    let foo: Foo2391 = Foo2391.Foo Foo2390.foo

    let tryGetFoo (foo: Foo2391) : Foo2390 option =
        match foo with
        | Foo2391.Foo foo -> Some foo
        | Foo2391.Bar -> None
