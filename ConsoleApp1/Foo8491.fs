namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8491 =
    | Foo of Foo8490
    | Bar

[<RequireQualifiedAccess>]
module Foo8491 =
    let foo: Foo8491 = Foo8491.Foo Foo8490.foo

    let tryGetFoo (foo: Foo8491) : Foo8490 option =
        match foo with
        | Foo8491.Foo foo -> Some foo
        | Foo8491.Bar -> None
