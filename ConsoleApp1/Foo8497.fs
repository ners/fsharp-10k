namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8497 = Foo of Foo8496 | Bar

[<RequireQualifiedAccess>]
module Foo8497 =
    let foo: Foo8497 = Foo8497.Foo Foo8496.foo
