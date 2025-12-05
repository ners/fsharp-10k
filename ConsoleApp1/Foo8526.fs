namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8526 =
    | Foo of Foo8525
    | Bar

[<RequireQualifiedAccess>]
module Foo8526 =
    let foo: Foo8526 = Foo8526.Foo Foo8525.foo

    let tryGetFoo (foo: Foo8526) : Foo8525 option =
        match foo with
        | Foo8526.Foo foo -> Some foo
        | Foo8526.Bar -> None
