namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8016 =
    | Foo of Foo8015
    | Bar

[<RequireQualifiedAccess>]
module Foo8016 =
    let foo: Foo8016 = Foo8016.Foo Foo8015.foo

    let tryGetFoo (foo: Foo8016) : Foo8015 option =
        match foo with
        | Foo8016.Foo foo -> Some foo
        | Foo8016.Bar -> None
