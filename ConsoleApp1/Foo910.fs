namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo910 = Foo of Foo909 | Bar

[<RequireQualifiedAccess>]
module Foo910 =
    let foo: Foo910 = Foo910.Foo Foo909.foo
