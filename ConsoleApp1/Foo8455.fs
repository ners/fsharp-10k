namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8455 =
    | Foo of Foo8454
    | Bar

[<RequireQualifiedAccess>]
module Foo8455 =
    let foo: Foo8455 = Foo8455.Foo Foo8454.foo

    let tryGetFoo (foo: Foo8455) : Foo8454 option =
        match foo with
        | Foo8455.Foo foo -> Some foo
        | Foo8455.Bar -> None
