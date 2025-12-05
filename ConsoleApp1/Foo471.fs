namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo471 =
    | Foo of Foo470
    | Bar

[<RequireQualifiedAccess>]
module Foo471 =
    let foo: Foo471 = Foo471.Foo Foo470.foo

    let tryGetFoo (foo: Foo471) : Foo470 option =
        match foo with
        | Foo471.Foo foo -> Some foo
        | Foo471.Bar -> None
