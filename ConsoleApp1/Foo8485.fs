namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8485 =
    | Foo of Foo8484
    | Bar

[<RequireQualifiedAccess>]
module Foo8485 =
    let foo: Foo8485 = Foo8485.Foo Foo8484.foo

    let tryGetFoo (foo: Foo8485) : Foo8484 option =
        match foo with
        | Foo8485.Foo foo -> Some foo
        | Foo8485.Bar -> None
