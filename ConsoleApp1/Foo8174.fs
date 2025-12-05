namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8174 =
    | Foo of Foo8173
    | Bar

[<RequireQualifiedAccess>]
module Foo8174 =
    let foo: Foo8174 = Foo8174.Foo Foo8173.foo

    let tryGetFoo (foo: Foo8174) : Foo8173 option =
        match foo with
        | Foo8174.Foo foo -> Some foo
        | Foo8174.Bar -> None
