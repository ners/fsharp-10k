namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9926 =
    | Foo of Foo9925
    | Bar

[<RequireQualifiedAccess>]
module Foo9926 =
    let foo: Foo9926 = Foo9926.Foo Foo9925.foo

    let tryGetFoo (foo: Foo9926) : Foo9925 option =
        match foo with
        | Foo9926.Foo foo -> Some foo
        | Foo9926.Bar -> None
