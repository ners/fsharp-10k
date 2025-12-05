namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8436 =
    | Foo of Foo8435
    | Bar

[<RequireQualifiedAccess>]
module Foo8436 =
    let foo: Foo8436 = Foo8436.Foo Foo8435.foo

    let tryGetFoo (foo: Foo8436) : Foo8435 option =
        match foo with
        | Foo8436.Foo foo -> Some foo
        | Foo8436.Bar -> None
