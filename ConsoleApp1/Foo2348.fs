namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2348 =
    | Foo of Foo2347
    | Bar

[<RequireQualifiedAccess>]
module Foo2348 =
    let foo: Foo2348 = Foo2348.Foo Foo2347.foo

    let tryGetFoo (foo: Foo2348) : Foo2347 option =
        match foo with
        | Foo2348.Foo foo -> Some foo
        | Foo2348.Bar -> None
