namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8615 =
    | Foo of Foo8614
    | Bar

[<RequireQualifiedAccess>]
module Foo8615 =
    let foo: Foo8615 = Foo8615.Foo Foo8614.foo

    let tryGetFoo (foo: Foo8615) : Foo8614 option =
        match foo with
        | Foo8615.Foo foo -> Some foo
        | Foo8615.Bar -> None
