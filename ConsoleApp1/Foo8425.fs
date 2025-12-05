namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8425 =
    | Foo of Foo8424
    | Bar

[<RequireQualifiedAccess>]
module Foo8425 =
    let foo: Foo8425 = Foo8425.Foo Foo8424.foo

    let tryGetFoo (foo: Foo8425) : Foo8424 option =
        match foo with
        | Foo8425.Foo foo -> Some foo
        | Foo8425.Bar -> None
