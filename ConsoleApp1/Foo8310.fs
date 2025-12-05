namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8310 =
    | Foo of Foo8309
    | Bar

[<RequireQualifiedAccess>]
module Foo8310 =
    let foo: Foo8310 = Foo8310.Foo Foo8309.foo

    let tryGetFoo (foo: Foo8310) : Foo8309 option =
        match foo with
        | Foo8310.Foo foo -> Some foo
        | Foo8310.Bar -> None
