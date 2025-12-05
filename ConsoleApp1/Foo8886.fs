namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8886 =
    | Foo of Foo8885
    | Bar

[<RequireQualifiedAccess>]
module Foo8886 =
    let foo: Foo8886 = Foo8886.Foo Foo8885.foo

    let tryGetFoo (foo: Foo8886) : Foo8885 option =
        match foo with
        | Foo8886.Foo foo -> Some foo
        | Foo8886.Bar -> None
