namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9925 =
    | Foo of Foo9924
    | Bar

[<RequireQualifiedAccess>]
module Foo9925 =
    let foo: Foo9925 = Foo9925.Foo Foo9924.foo

    let tryGetFoo (foo: Foo9925) : Foo9924 option =
        match foo with
        | Foo9925.Foo foo -> Some foo
        | Foo9925.Bar -> None
