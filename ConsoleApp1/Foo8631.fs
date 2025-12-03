namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8631 = Foo of Foo8630 | Bar

[<RequireQualifiedAccess>]
module Foo8631 =
    let foo: Foo8631 = Foo8631.Foo Foo8630.foo
