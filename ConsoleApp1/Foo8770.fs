namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8770 = Foo of Foo8769 | Bar

[<RequireQualifiedAccess>]
module Foo8770 =
    let foo: Foo8770 = Foo8770.Foo Foo8769.foo
