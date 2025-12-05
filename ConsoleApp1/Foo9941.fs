namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9941 =
    | Foo of Foo9940
    | Bar

[<RequireQualifiedAccess>]
module Foo9941 =
    let foo: Foo9941 = Foo9941.Foo Foo9940.foo

    let tryGetFoo (foo: Foo9941) : Foo9940 option =
        match foo with
        | Foo9941.Foo foo -> Some foo
        | Foo9941.Bar -> None
