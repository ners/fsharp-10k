namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8357 =
    | Foo of Foo8356
    | Bar

[<RequireQualifiedAccess>]
module Foo8357 =
    let foo: Foo8357 = Foo8357.Foo Foo8356.foo

    let tryGetFoo (foo: Foo8357) : Foo8356 option =
        match foo with
        | Foo8357.Foo foo -> Some foo
        | Foo8357.Bar -> None
