namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8776 =
    | Foo of Foo8775
    | Bar

[<RequireQualifiedAccess>]
module Foo8776 =
    let foo: Foo8776 = Foo8776.Foo Foo8775.foo

    let tryGetFoo (foo: Foo8776) : Foo8775 option =
        match foo with
        | Foo8776.Foo foo -> Some foo
        | Foo8776.Bar -> None
