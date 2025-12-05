namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2349 =
    | Foo of Foo2348
    | Bar

[<RequireQualifiedAccess>]
module Foo2349 =
    let foo: Foo2349 = Foo2349.Foo Foo2348.foo

    let tryGetFoo (foo: Foo2349) : Foo2348 option =
        match foo with
        | Foo2349.Foo foo -> Some foo
        | Foo2349.Bar -> None
