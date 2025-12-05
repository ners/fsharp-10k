namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8036 =
    | Foo of Foo8035
    | Bar

[<RequireQualifiedAccess>]
module Foo8036 =
    let foo: Foo8036 = Foo8036.Foo Foo8035.foo

    let tryGetFoo (foo: Foo8036) : Foo8035 option =
        match foo with
        | Foo8036.Foo foo -> Some foo
        | Foo8036.Bar -> None
