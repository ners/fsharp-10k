namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8465 =
    | Foo of Foo8464
    | Bar

[<RequireQualifiedAccess>]
module Foo8465 =
    let foo: Foo8465 = Foo8465.Foo Foo8464.foo

    let tryGetFoo (foo: Foo8465) : Foo8464 option =
        match foo with
        | Foo8465.Foo foo -> Some foo
        | Foo8465.Bar -> None
