namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5931 =
    | Foo of Foo5930
    | Bar

[<RequireQualifiedAccess>]
module Foo5931 =
    let foo: Foo5931 = Foo5931.Foo Foo5930.foo

    let tryGetFoo (foo: Foo5931) : Foo5930 option =
        match foo with
        | Foo5931.Foo foo -> Some foo
        | Foo5931.Bar -> None
