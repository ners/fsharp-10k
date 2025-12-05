namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5349 =
    | Foo of Foo5348
    | Bar

[<RequireQualifiedAccess>]
module Foo5349 =
    let foo: Foo5349 = Foo5349.Foo Foo5348.foo

    let tryGetFoo (foo: Foo5349) : Foo5348 option =
        match foo with
        | Foo5349.Foo foo -> Some foo
        | Foo5349.Bar -> None
