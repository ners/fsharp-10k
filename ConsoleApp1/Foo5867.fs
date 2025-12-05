namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5867 =
    | Foo of Foo5866
    | Bar

[<RequireQualifiedAccess>]
module Foo5867 =
    let foo: Foo5867 = Foo5867.Foo Foo5866.foo

    let tryGetFoo (foo: Foo5867) : Foo5866 option =
        match foo with
        | Foo5867.Foo foo -> Some foo
        | Foo5867.Bar -> None
