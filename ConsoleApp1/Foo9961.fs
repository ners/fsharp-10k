namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9961 =
    | Foo of Foo9960
    | Bar

[<RequireQualifiedAccess>]
module Foo9961 =
    let foo: Foo9961 = Foo9961.Foo Foo9960.foo

    let tryGetFoo (foo: Foo9961) : Foo9960 option =
        match foo with
        | Foo9961.Foo foo -> Some foo
        | Foo9961.Bar -> None
