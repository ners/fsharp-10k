namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8259 =
    | Foo of Foo8258
    | Bar

[<RequireQualifiedAccess>]
module Foo8259 =
    let foo: Foo8259 = Foo8259.Foo Foo8258.foo

    let tryGetFoo (foo: Foo8259) : Foo8258 option =
        match foo with
        | Foo8259.Foo foo -> Some foo
        | Foo8259.Bar -> None
