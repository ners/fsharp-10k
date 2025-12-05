namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8471 =
    | Foo of Foo8470
    | Bar

[<RequireQualifiedAccess>]
module Foo8471 =
    let foo: Foo8471 = Foo8471.Foo Foo8470.foo

    let tryGetFoo (foo: Foo8471) : Foo8470 option =
        match foo with
        | Foo8471.Foo foo -> Some foo
        | Foo8471.Bar -> None
