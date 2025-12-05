namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8610 =
    | Foo of Foo8609
    | Bar

[<RequireQualifiedAccess>]
module Foo8610 =
    let foo: Foo8610 = Foo8610.Foo Foo8609.foo

    let tryGetFoo (foo: Foo8610) : Foo8609 option =
        match foo with
        | Foo8610.Foo foo -> Some foo
        | Foo8610.Bar -> None
