namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8588 =
    | Foo of Foo8587
    | Bar

[<RequireQualifiedAccess>]
module Foo8588 =
    let foo: Foo8588 = Foo8588.Foo Foo8587.foo

    let tryGetFoo (foo: Foo8588) : Foo8587 option =
        match foo with
        | Foo8588.Foo foo -> Some foo
        | Foo8588.Bar -> None
