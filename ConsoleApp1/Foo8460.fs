namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8460 =
    | Foo of Foo8459
    | Bar

[<RequireQualifiedAccess>]
module Foo8460 =
    let foo: Foo8460 = Foo8460.Foo Foo8459.foo

    let tryGetFoo (foo: Foo8460) : Foo8459 option =
        match foo with
        | Foo8460.Foo foo -> Some foo
        | Foo8460.Bar -> None
