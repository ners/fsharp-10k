namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo425 =
    | Foo of Foo424
    | Bar

[<RequireQualifiedAccess>]
module Foo425 =
    let foo: Foo425 = Foo425.Foo Foo424.foo

    let tryGetFoo (foo: Foo425) : Foo424 option =
        match foo with
        | Foo425.Foo foo -> Some foo
        | Foo425.Bar -> None
