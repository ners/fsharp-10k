namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8472 =
    | Foo of Foo8471
    | Bar

[<RequireQualifiedAccess>]
module Foo8472 =
    let foo: Foo8472 = Foo8472.Foo Foo8471.foo

    let tryGetFoo (foo: Foo8472) : Foo8471 option =
        match foo with
        | Foo8472.Foo foo -> Some foo
        | Foo8472.Bar -> None
