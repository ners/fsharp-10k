namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6391 =
    | Foo of Foo6390
    | Bar

[<RequireQualifiedAccess>]
module Foo6391 =
    let foo: Foo6391 = Foo6391.Foo Foo6390.foo

    let tryGetFoo (foo: Foo6391) : Foo6390 option =
        match foo with
        | Foo6391.Foo foo -> Some foo
        | Foo6391.Bar -> None
