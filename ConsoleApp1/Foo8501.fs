namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8501 = Foo of Foo8500 | Bar

[<RequireQualifiedAccess>]
module Foo8501 =
    let foo: Foo8501 = Foo8501.Foo Foo8500.foo
