namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8693 =
    | Foo of Foo8692
    | Bar

[<RequireQualifiedAccess>]
module Foo8693 =
    let foo: Foo8693 = Foo8693.Foo Foo8692.foo

    let tryGetFoo (foo: Foo8693) : Foo8692 option =
        match foo with
        | Foo8693.Foo foo -> Some foo
        | Foo8693.Bar -> None
