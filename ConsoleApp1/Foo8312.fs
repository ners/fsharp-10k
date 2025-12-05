namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8312 =
    | Foo of Foo8311
    | Bar

[<RequireQualifiedAccess>]
module Foo8312 =
    let foo: Foo8312 = Foo8312.Foo Foo8311.foo

    let tryGetFoo (foo: Foo8312) : Foo8311 option =
        match foo with
        | Foo8312.Foo foo -> Some foo
        | Foo8312.Bar -> None
