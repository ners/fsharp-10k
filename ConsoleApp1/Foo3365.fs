namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3365 = Foo of Foo3364 | Bar

[<RequireQualifiedAccess>]
module Foo3365 =
    let foo: Foo3365 = Foo3365.Foo Foo3364.foo
