namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9080 =
    | Foo of Foo9079
    | Bar

[<RequireQualifiedAccess>]
module Foo9080 =
    let foo: Foo9080 = Foo9080.Foo Foo9079.foo

    let tryGetFoo (foo: Foo9080) : Foo9079 option =
        match foo with
        | Foo9080.Foo foo -> Some foo
        | Foo9080.Bar -> None
