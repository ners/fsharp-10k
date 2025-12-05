namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo939 =
    | Foo of Foo938
    | Bar

[<RequireQualifiedAccess>]
module Foo939 =
    let foo: Foo939 = Foo939.Foo Foo938.foo

    let tryGetFoo (foo: Foo939) : Foo938 option =
        match foo with
        | Foo939.Foo foo -> Some foo
        | Foo939.Bar -> None
