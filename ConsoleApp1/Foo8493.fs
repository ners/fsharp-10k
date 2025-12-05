namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8493 =
    | Foo of Foo8492
    | Bar

[<RequireQualifiedAccess>]
module Foo8493 =
    let foo: Foo8493 = Foo8493.Foo Foo8492.foo

    let tryGetFoo (foo: Foo8493) : Foo8492 option =
        match foo with
        | Foo8493.Foo foo -> Some foo
        | Foo8493.Bar -> None
