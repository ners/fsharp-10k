namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8809 =
    | Foo of Foo8808
    | Bar

[<RequireQualifiedAccess>]
module Foo8809 =
    let foo: Foo8809 = Foo8809.Foo Foo8808.foo

    let tryGetFoo (foo: Foo8809) : Foo8808 option =
        match foo with
        | Foo8809.Foo foo -> Some foo
        | Foo8809.Bar -> None
