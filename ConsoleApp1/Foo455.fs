namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo455 =
    | Foo of Foo454
    | Bar

[<RequireQualifiedAccess>]
module Foo455 =
    let foo: Foo455 = Foo455.Foo Foo454.foo

    let tryGetFoo (foo: Foo455) : Foo454 option =
        match foo with
        | Foo455.Foo foo -> Some foo
        | Foo455.Bar -> None
