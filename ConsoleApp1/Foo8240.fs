namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8240 =
    | Foo of Foo8239
    | Bar

[<RequireQualifiedAccess>]
module Foo8240 =
    let foo: Foo8240 = Foo8240.Foo Foo8239.foo

    let tryGetFoo (foo: Foo8240) : Foo8239 option =
        match foo with
        | Foo8240.Foo foo -> Some foo
        | Foo8240.Bar -> None
