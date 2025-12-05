namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8037 =
    | Foo of Foo8036
    | Bar

[<RequireQualifiedAccess>]
module Foo8037 =
    let foo: Foo8037 = Foo8037.Foo Foo8036.foo

    let tryGetFoo (foo: Foo8037) : Foo8036 option =
        match foo with
        | Foo8037.Foo foo -> Some foo
        | Foo8037.Bar -> None
