namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8160 =
    | Foo of Foo8159
    | Bar

[<RequireQualifiedAccess>]
module Foo8160 =
    let foo: Foo8160 = Foo8160.Foo Foo8159.foo

    let tryGetFoo (foo: Foo8160) : Foo8159 option =
        match foo with
        | Foo8160.Foo foo -> Some foo
        | Foo8160.Bar -> None
