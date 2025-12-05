namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9927 =
    | Foo of Foo9926
    | Bar

[<RequireQualifiedAccess>]
module Foo9927 =
    let foo: Foo9927 = Foo9927.Foo Foo9926.foo

    let tryGetFoo (foo: Foo9927) : Foo9926 option =
        match foo with
        | Foo9927.Foo foo -> Some foo
        | Foo9927.Bar -> None
