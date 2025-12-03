namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5451 = Foo of Foo5450 | Bar

[<RequireQualifiedAccess>]
module Foo5451 =
    let foo: Foo5451 = Foo5451.Foo Foo5450.foo
